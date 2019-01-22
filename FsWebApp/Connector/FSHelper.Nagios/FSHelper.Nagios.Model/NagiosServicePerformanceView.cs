using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Foreshow.Helper;
using FSHelper.Nagios.Model.Helper;
using log4net;
using Newtonsoft.Json;

namespace FSHelper.Nagios.Model
{
    #region

    

    #endregion

    public class NagiosServicePerformanceView : NagiosServiceStateView
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        [JsonIgnore]
        public virtual List<NagiosPerfValue> PerfValues
        {
            get
            {
                var nagiosPerfValueList = new List<NagiosPerfValue>();

                foreach (var perfDic in ServicePerfData.PerfDataToDictionary(MainSplitBy,SubSplitBy))
                {
                    var description = perfDic.Key;
                    var unit = string.Empty;
                    var valNum = 0;
                    var diffVal = perfDic.Value.Split(SubSplitBy);
                    foreach (var s in diffVal)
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
                        if (diffVal.Count() > 1)
                        {
                            nagiosPerfValueList.Add(new NagiosPerfValue(n.TryGetDouble(), unit,
                                $"{description}@v{valNum}"));
                        }
                        else
                        {
                            nagiosPerfValueList.Add(new NagiosPerfValue(n.TryGetDouble(), unit, $"{description}"));
                        }

                        valNum++;
                    }
                }
                return nagiosPerfValueList;
            }
        }

        [JsonIgnore]
        public string MainSplitBy { get; set; } = "&";

        [JsonIgnore]
        public string SubSplitBy { get; set; } = "|";

        private Dictionary<string, string> PerfDataToDictionary(string perfData)
        {
            if (perfData == null)
            {
                throw new ArgumentNullException("perfData");
            }

            if (perfData.Length == 0)
            {
                return new Dictionary<string, string>();
            }

            //return
            //    PerfDataToQueryString(perfData)
            //        .Split(new[] { '&', ';' }, StringSplitOptions.RemoveEmptyEntries)
            //        .Select(kvp => kvp.Split(new[] { '=' }, StringSplitOptions.RemoveEmptyEntries))
            //        .ToDictionary(
            //            kvp => kvp[0],
            //            kvp =>
            //            kvp.Length > 2 ? string.Join("=", kvp, 1, kvp.Length - 1) : (kvp.Length > 1 ? kvp[1] : ""));

            var data = PerfDataToQueryString(perfData)
                .Split(new[] {'&', ';'}, StringSplitOptions.RemoveEmptyEntries)
                .Select(kvp => kvp.Split(new[] {'='}, StringSplitOptions.RemoveEmptyEntries));
            var perfDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                //https://stackoverflow.com/questions/3319016/convert-list-to-dictionary-using-linq-and-not-worrying-about-duplicates
                foreach (var d in data)
                {
                    perfDic[d[0]] = d.Length > 2
                        ? string.Join("=", d, 1, d.Length - 1)
                        : d.Length > 1 ? d[1] : "";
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

        private string PerfDataToQueryString(string perfData)
        {
            if (perfData == null)
            {
                throw new ArgumentNullException("perfData");
            }
            if (perfData.Length == 0)
            {
                return string.Empty;
            }

            var patternKeySpace = @".+?=.+?\s+";
            var perfList = new List<string>();

            perfData += " "; //add last space.
            foreach (Match regMatch in perfData.RegMatchs(patternKeySpace))
            {
                perfData.Replace(regMatch.Value, string.Empty);
                perfList.Add(
                    regMatch.Value.Trim().Replace(";", SubSplitBy).Replace(" ", "_").Replace("'", string.Empty));
            }
            return perfList.Join(MainSplitBy);
        }
    }
}