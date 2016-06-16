using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;

namespace SiteScope.Api.Debug.Helper
{
    public static class SiteScopePerformanceDataExtensions
    {
        public static string ToAnalysisString(this List<SiteScopePerformanceData> data, int lastMin, double start, double end, DateTime now, string debugFile)
        {
            if (data.Any())
            {
                return "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}".FormatString(
                                                     lastMin,
                                                     data.Count,
                                                     start.ToString("0"),
                                                     end.ToString("0"),
                                                     data.Min(m => m.UnixTime),
                                                     data.Max(m => m.UnixTime),
                                                     data.Min(m => m.UpdateTime).ToString("yyyy-M-dd HH:mm:ss"),
                                                     data.Max(m => m.UpdateTime).ToString("yyyy-M-dd HH:mm:ss"),
                                                     now.ToString("yyyy-M-dd HH:mm:ss"),
                                                     (DateTime.Now - data.Min(m => m.UpdateTime) ).TotalMinutes.ToString("0"),
                                                     debugFile
                                                     );
            }
            else
            {
                return "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}".FormatString(
                                                      lastMin,
                                                      0,
                                                     start.ToString("0"),
                                                     end.ToString("0"),
                                                      "NA",
                                                      "NA",
                                                      "NA",
                                                      "NA",
                                                      now.ToString("yyyy-M-dd HH:mm:ss"),
                                                      "NA",
                                                      debugFile
                                                      );
            }
        }
        public static string ToCsv(this List<SiteScopePerformanceData> data)
        {
            var csv = new StringBuilder();

            csv.AppendFormat(
                    "{0},{1},{2}({3}),{4},{5},{6},{7},{8},{9},{10}{11}",
                    "Group name",
                    "Monitor Name",
                    "Monitor Target",
                    "IP",
                    "Monitor Type",
                    "Counter Name",
                    "Value",
                    "UnixTime",
                    "Time",
                    "Current Time",
                    "Age",
                    Environment.NewLine);

            foreach (var siteScopePerformanceData in data
                .OrderBy(o => o.GroupName)
                .ThenBy(o=> o.MonitorName)
                .ThenBy(o => o.MonitorTargetName)
                .ThenBy(o => o.MonitorType)
                .ThenBy(o => o.CounterName))
            {
                csv.AppendFormat(
                                    "{0},{1},{2}({3}),{4},{5},{6},{7},{8},{9},{10}{11}",
                                    siteScopePerformanceData.GroupName,
                                    siteScopePerformanceData.MonitorName,
                                    siteScopePerformanceData.MonitorTargetName,
                                    siteScopePerformanceData.MonitorTargetIp,
                                    siteScopePerformanceData.MonitorType,
                                    siteScopePerformanceData.CounterName,
                                    siteScopePerformanceData.Value,
                                    siteScopePerformanceData.UnixTime,
                                    siteScopePerformanceData.UpdateTime.ToString("yyyy-M-dd HH:mm:ss"),
                                    DateTime.Now.ToString("yyyy-M-dd HH:mm:ss"),
                                    (DateTime.Now - siteScopePerformanceData.UpdateTime).TotalMinutes.ToString("0"),
                                    Environment.NewLine
                                            );
            }
            return csv.ToString();
        }
        }
}
