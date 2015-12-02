using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FSHelper.Nagios.Model;
using log4net;

namespace FSHelper.Nagios.Repository.Helper
{
    using System.Text.RegularExpressions;



    public static class NagiosExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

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
        public static NagiosServicePerformanceViews ToPerformanceViews(this List<NagiosServiceStateView> nagiosServicesList)
        {
            return new NagiosServicePerformanceViews(nagiosServicesList.Select(s => s.ToPerformanceView()));
        }
        public static NagiosServicePerformanceViews ToPerformanceViews(this NagiosServiceStateViews nagiosServicesList)
        {
            try
            {
                if (nagiosServicesList.IsNull() || !nagiosServicesList.Any())
                {
                    Logger.Warn("ToPerformanceViews Warn: No nagios Service Data?" );
                    return new NagiosServicePerformanceViews();
                }
                var perfNotEmpty = nagiosServicesList.Where(p => !p.ServicePerfData.IsEmpty());

                if (perfNotEmpty.Any())
                    return new NagiosServicePerformanceViews(perfNotEmpty
                    .Select(s => s.ToPerformanceView()));
            }
            catch (Exception exp) 
            {
               Logger.Error("ToPerformanceViews Error".Add(
                   exp.Message
                   ),exp);
            }
            

            return new NagiosServicePerformanceViews();
        }

        public static List<NagiosPerfValue> GetPerfValues(this string perfData, string mainSplitBy = "&", string subSplitBy = "|")
        {
            var nagiosPerfValueList = new List<NagiosPerfValue>();

            foreach (var perfDic in perfData.PerfDataToDictionary(mainSplitBy,subSplitBy))
            {
                var description = perfDic.Key;
                var unit = String.Empty;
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
                   
                     if((mt.Groups[5].Value).Length > 0 )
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
                         description + "#" + valNum);
                     valNum++;
                     nagiosPerfValueList.Add(nagiosPerfValue);
                 }
            }
            return nagiosPerfValueList;

        }


        
        public static Dictionary<string, string> PerfDataToDictionary(this string perfData, string mainSplitBy = "&", string subSplitBy = "|")
        {
            if (perfData == null)
                throw new ArgumentNullException("perfData");

            if (perfData.Length == 0)
                return new Dictionary<string, string>();

            return perfData
                             .PerfDataToQueryString()
                            .Split(new[] { '&', ';' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(kvp => kvp.Split(new[] { '=' }, StringSplitOptions.RemoveEmptyEntries))
                            .ToDictionary(kvp => kvp[0],
                                          kvp => kvp.Length > 2 ? string.Join("=", kvp, 1, kvp.Length - 1) : (kvp.Length > 1 ? kvp[1] : ""));

        }

        public static string PerfDataToQueryString(this string perfData, string mainSplitBy = "&", string subSplitBy = "|")
        {
            if (perfData == null)
                throw new ArgumentNullException("perfData");
            if (perfData.Length == 0) return String.Empty;

            var patternKeySpace = @".+?=.+?\s+";
            var perfList = new List<string>();
            
            perfData += " "; //add last space.
            foreach (Match regMatch in perfData.RegMatchs(patternKeySpace))
            {
                perfData.Replace(regMatch.Value, String.Empty);
                perfList.Add(regMatch.Value.Trim()
                                                .Replace(";",subSplitBy)
                                                .Replace(" ","_")
                                                .Replace("'",String.Empty)
                                                );
            }
            return perfList.Join("&");
        }

        public static NagiosServiceStateViews Filter(this NagiosServiceStateViews serviceStateViews, NagiosServiceStateFilter filter)
        {

            try
            {
                if (filter.IsNull()) return serviceStateViews;
                if(filter.IsEmpty) return serviceStateViews;

                var filterNode = serviceStateViews
                    .Where(
                    s => (
                        (filter.HostAlias.IsNull() || !filter.HostAlias.Any())
                        || filter.HostAlias.Trim()
                            .Split(filter.SplitBy)
                            .Any(
                            f => s.HostAlias.Contains(f,StringComparison.OrdinalIgnoreCase))
                            )
                      &&(
                        (filter.HostGroup.IsNull() || !filter.HostGroup.Any())
                        || filter.HostGroup.Trim()
                            .Split(filter.SplitBy)
                            .Any(f => s.HostGroup.Contains(f,StringComparison.OrdinalIgnoreCase))
                      )
                      && (
                         (filter.ServiceDisplayName.IsNull() || !filter.ServiceDisplayName.Any())
                        || filter.ServiceDisplayName.Trim()
                            .Split(filter.SplitBy)
                            .Any(f => s.ServiceDisplayName.Contains(f, StringComparison.OrdinalIgnoreCase))
                      ) 
                      && (
                        (filter.HostAddress.IsNull() || !filter.HostAddress.Any())
                        || filter.HostAddress.Trim()
                            .Split(filter.SplitBy)
                            .Any(f => s.HostAddress.Contains(f, StringComparison.OrdinalIgnoreCase))
                      )
                      && (
                        filter.ServiceCurrentStateRange.IsNull()
                        || filter.ServiceCurrentStateRange.Includes(s.ServiceCurrentState)
                      )
                      && (
                        (filter.ServiceOutput.IsNull() || !filter.ServiceOutput.Any())
                        || filter.ServiceOutput.Trim()
                            .Split(filter.SplitBy)
                            .Any(f => s.ServiceOutput.Contains(f, StringComparison.OrdinalIgnoreCase))
                      )
                      && (
                        (filter.ServicePerfData.IsNull() || !filter.ServicePerfData.Any())
                        || filter.ServicePerfData.Trim()
                            .Split(filter.SplitBy)
                            .Any(f => s.ServicePerfData.Contains(f, StringComparison.OrdinalIgnoreCase))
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
                    Logger.Error("Filter: Error" + exp.Message , exp);
                return new NagiosServiceStateViews();
            }
           
        }


        public static NagiosServiceStateViews ToNagiosServices(this List<NagiosServiceStateView> nagiosServicesList)
        {
            return new NagiosServiceStateViews(nagiosServicesList);
        }

        public static string ToConnectionString(this MySqlDbSetting dbSetting)
        {
            //https://www.connectionstrings.com/mysql/
            return "server={0};port={1};database={2};uid={3};Pwd={4};".FormatString(
                dbSetting.Server, dbSetting.Port, dbSetting.Database, dbSetting.UserName, dbSetting.Password
                );
        }
    }
}
