using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Foreshow.Helper;
using log4net;

namespace FSHelper.Icinga.Model.Helper
{
    public static class IcingaServicePerformanceExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static Dictionary<string, string> PerfDataToDictionary(this string perfData, string mainSplitBy = "&",
            string subSplitBy = "|")
        {
            if (perfData == null)
            {
                throw new ArgumentNullException("perfData");
            }
            var perfDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (perfData.Length == 0)
            {
                perfData = "empty=-999;-999;-999;-999";
            }

            var data = perfData.PerfDataToQueryString(mainSplitBy, subSplitBy)
                .Split(new[] {'&', ';'}, StringSplitOptions.RemoveEmptyEntries)
                .Select(kvp => kvp.Split(new[] {'='}, StringSplitOptions.RemoveEmptyEntries));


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

        public static string PerfDataToQueryString(this string perfData, string mainSplitBy = "&",
            string subSplitBy = "|")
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
            perfData = perfData.RegReplace(";{2,}", " ");

            perfData += " "; //add last space.
            foreach (Match regMatch in perfData.RegMatchs(patternKeySpace))
            {
                perfData.Replace(regMatch.Value, string.Empty);
                perfList.Add(
                    regMatch.Value.Trim()
                        .Replace(";", subSplitBy)
                        .Replace(" ", "_")
                        .Replace(",", string.Empty)
                        .Replace("'", string.Empty));
            }
            return perfList.Join(mainSplitBy);
        }
    }
}