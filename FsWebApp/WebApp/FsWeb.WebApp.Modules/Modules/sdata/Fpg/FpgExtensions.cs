namespace FsWeb.WebApp.Modules.Modules.sdata.Fpg
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Text.RegularExpressions;

    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.WebApp.Modules.Helper;

    using Nancy.Extensions;

    #endregion

    public static class FpgExtensions
    {
        public static TopNAnalysisView ToFpgPerformanceFormat(
            this IQueryable<FsPerformanceView> perfView,
            ApiRequestConfig config)
        {

                        
            var topAnalysisView = new TopNAnalysisView();
            topAnalysisView.LastUpdateTime = perfView.Max(m => m.ModificationTime);
            topAnalysisView.AlertState = perfView.Min(a => a.AlertState);
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
            var fpgFormat =
                perfView.OrderBy(o => o.HostAlias)
                    .ThenBy(o => o.DisplayName)
                    .GroupBy(g => g.HostAlias)
                    .Select(
                        s =>
                        new
                            {
                                HostAlias = s.Key.MultipleReplace(replace,RegexOptions.IgnoreCase),
                                AlertState = s.Min(a => a.AlertState),
                                AlertDesc = s.OrderBy(a => a.AlertState).Select(a => a.AlertStateDesc).FirstOrDefault(),
                                CpuUsage =
                            s.Where(w => w.ObjectName.Match("% Processor Time", RegexOptions.IgnoreCase))
                            .OrderByDescending(o => o.ModificationTime)
                            .Select(v => v.Value)
                            .FirstOrDefault(),
                                MemoryUsage =
                            s.Where(w => w.ObjectName.Match("PercentMemoryUsed", RegexOptions.IgnoreCase))
                            .OrderByDescending(o => o.ModificationTime)
                            .Select(v => v.Value)
                            .FirstOrDefault(),
                                DiskUsage =
                            s.Where(w => w.ObjectName.Match("% Free Space", RegexOptions.IgnoreCase))
                            .Select(d => new { d.DisplayName, Value = 100 - d.Value })
                            .ToList(),
                            DiskTime =
                            s.Where(w => w.ObjectName.Match("% idle Time", RegexOptions.IgnoreCase))
                            .Select(d => new { d.DisplayName,Value = (100 - d.Value) > 0 ? (100 - d.Value) : 0 })
                            .ToList() 
                            });


            topAnalysisView.TotalCount = fpgFormat.Count();

            var listToReturn = new List<Object>();

            foreach (var fpg in fpgFormat)
            {
                var i = 0;

                foreach (var disk in fpg.DiskUsage)
                {
                    ExpandoObject objectToReturn = new ExpandoObject();
                    ((IDictionary<String, Object>)objectToReturn).Add("A-HostAlias", fpg.HostAlias);
                    ((IDictionary<String, Object>)objectToReturn).Add(
                        "B-AlertDesc",
                        (i > 0) ? string.Empty : fpg.AlertDesc);

                    ((IDictionary<String, Object>)objectToReturn).Add(
                        "B-AlertState",
                        (i > 0) ? string.Empty : fpg.AlertState.Value.ToString("0"));
                    ((IDictionary<String, Object>)objectToReturn).Add(
                        "C-CpuUsage",
                        (i > 0) ? string.Empty : fpg.CpuUsage.ToString("0.00"));
                    ((IDictionary<String, Object>)objectToReturn).Add(
                        "D-MemoryUsage",
                        (i > 0) ? string.Empty : fpg.MemoryUsage.ToString("0.00"));
                    ((IDictionary<String, Object>)objectToReturn).Add("E-DiskDisplayName", disk.DisplayName);
                    ((IDictionary<String, Object>)objectToReturn).Add("F-DiskUsage", disk.Value.ToString("0.00"));
                    var firstOrDefault = fpg.DiskTime
                        .FirstOrDefault(w => w.DisplayName == disk.DisplayName);
                    ((IDictionary<String, Object>)objectToReturn).Add("G-DiskTime", firstOrDefault !=null ? firstOrDefault
                                                                                                                       .Value.ToString("0.00")
                                                                                            : string.Empty
                            );

                    listToReturn.Add(objectToReturn);
                    i++;
                }
            }
            topAnalysisView.TopNArray = listToReturn;
            return topAnalysisView;


        }

        public static TopNAnalysisView ToWinRtFormat(
            this IQueryable<FsPerformanceView> perfView,
            ApiRequestConfig config)
        {
            var pattern =
                @".*\((.*)\)_(.*) <Availability \((.*?)\).*(Step.*?):(.*)>|.*\((.*)\)_(.*) <Availability.*(Step.*?):(.*)>";

            //FPG-WINRT(LE)_ERP-EnvTestU4r <Availability (LEAS13)Step 2: Run ERP env test report>
            //FPG-WINRT(QS)_Notes-LeaveFormU1 <Availability Step 2: Select leave form function>
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);

            var winRtData = new List<dynamic>();
            foreach (var item in
                perfView.Where(w => w.MonitorName.Match("WINRT.*Availability", RegexOptions.IgnoreCase))
                    .ApplySort(config.Sort)
                    .Select(s => new { s.MonitorName, s.Value, s.ModificationTime }))
            {
                var matches = item.MonitorName.RegMatchs(pattern);
                Match match = matches[0];
                var group = string.Empty;
                var step = string.Empty;
                var description = string.Empty;
                if (match.Groups[3].Success)
                {
                    group = match.Groups[3].Value + "_" + match.Groups[2].Value;
                    step = match.Groups[4].Value;
                    description = match.Groups[5].Value.Trim();
                }
                else
                {
                    group = match.Groups[6].Value + "_" + match.Groups[7].Value;
                    step = match.Groups[8].Value;
                    description = match.Groups[9].Value.Trim();
                }

                AlertState alert = (item.Value == 0) ? AlertState.OffLine : AlertState.OnLine;
                var alertColor = (item.Value == 0) ? config.OffLineColor : config.OnLineColor;

                winRtData.Add(
                    new
                        {
                            group = group.MultipleReplace(replace),
                            step,
                            description = description.MultipleReplace(replace),
                            AlertState = alert,
                            AlertDescription = alert.ToString(),
                            AlertColor = alertColor,
                            item.ModificationTime,
                            item.MonitorName
                        });
            }
            var winRtFormat =
                winRtData.GroupBy(s => new { s.group })
                    .Select(
                        g =>
                        new FpgWinRtView
                            {
                                DisplayName = g.Key.group,
                                ModificationTime = g.Max(m => m.ModificationTime),
                                AlertState = g.Min(a => a.AlertState) ?? AlertState.Unknown,
                                AlertColor =
                                    g.Min(a => a.AlertState) == AlertState.OffLine
                                        ? config.OffLineColor
                                        : config.OnLineColor,
                                Step1 =
                                    g.Where(s => s.step == "Step 1")
                                    .Select(s => s.description)
                                    .FirstOrDefault(),
                                Step1AlertState =
                                    g.Where(s => s.step == "Step 1")
                                    .Select(s => s.AlertState)
                                    .DefaultIfEmpty(AlertState.Unknown)
                                    .First(),
                                Step1AlertColor =
                                    g.Where(s => s.step == "Step 1")
                                    .Select(s => s.AlertColor)
                                    .DefaultIfEmpty(config.UnkownColor)
                                    .First(),
                                Step1AlertDescription =
                                    g.Where(s => s.step == "Step 1")
                                    .Select(s => s.AlertDescription)
                                    .DefaultIfEmpty(config.UnkownColor.ToString())
                                    .First(),
                                Step2 =
                                    g.Where(s => s.step == "Step 2")
                                    .Select(s => s.description)
                                    .FirstOrDefault(),
                                Step2AlertState =
                                    g.Where(s => s.step == "Step 2")
                                    .Select(s => s.AlertState)
                                    .DefaultIfEmpty(AlertState.Unknown)
                                    .First(),
                                Step2AlertColor =
                                    g.Where(s => s.step == "Step 2")
                                    .Select(s => s.AlertColor)
                                    .DefaultIfEmpty(config.UnkownColor)
                                    .First(),
                                Step2AlertDescription =
                                    g.Where(s => s.step == "Step 2")
                                    .Select(s => s.AlertDescription)
                                    .DefaultIfEmpty(config.UnkownColor.ToString())
                                    .First(),
                                Step3 =
                                    g.Where(s => s.step == "Step 3")
                                    .Select(s => s.description)
                                    .FirstOrDefault(),
                                Step3AlertState =
                                    g.Where(s => s.step == "Step 3")
                                    .Select(s => s.AlertState)
                                    .DefaultIfEmpty(AlertState.Unknown)
                                    .First(),
                                Step3AlertColor =
                                    g.Where(s => s.step == "Step 3")
                                    .Select(s => s.AlertColor)
                                    .DefaultIfEmpty(config.UnkownColor)
                                    .First(),
                                Step3AlertDescription =
                                    g.Where(s => s.step == "Step 3")
                                    .Select(s => s.AlertDescription)
                                    .DefaultIfEmpty(config.UnkownColor.ToString())
                                    .First()
                            })
                    .ToList();

            var topAnalysis = new TopNAnalysisView
                                  {
                                      TotalCount = winRtFormat.Count(),
                                      AlertState = winRtFormat.Min(a => (int)a.AlertState),
                                      AlertStateColor =
                                          winRtFormat.Min(a => a.AlertState) == AlertState.OffLine
                                              ? config.OffLineColor
                                              : config.OnLineColor,
                                      LastUpdateTime = winRtFormat.Max(m => m.ModificationTime),
                                      AlertSummary =
                                          {
                                              OnLineCount =
                                                  winRtFormat.Count(
                                                      s => s.AlertState == AlertState.OnLine),
                                              OffLineCount =
                                                  winRtFormat.Count(
                                                      s => s.AlertState == AlertState.OffLine),
                                              UnKnownCount =
                                                  winRtFormat.Count(
                                                      s => s.AlertState == AlertState.Unknown),
                                              TotalCount = winRtFormat.Count()
                                          },
                                      TopNArray =
                                          winRtFormat.AsQueryable()
                                          .ApplySort(config.Sort)
                                          .DataShapedObject()
                                  };

            return topAnalysis;
        }

        public static TopNAnalysisView ToWinRtDataTableFormat(
            this IQueryable<FsPerformanceView> perfView,
            ApiRequestConfig config)
        {
            var pattern =
                @".*\((.*)\)_(.*) <Availability \((.*?)\).*(Step.*?):(.*)>|.*\((.*)\)_(.*) <Availability.*(Step.*?):(.*)>";

            //FPG-WINRT(LE)_ERP-EnvTestU4r <Availability (LEAS13)Step 2: Run ERP env test report>
            //FPG-WINRT(QS)_Notes-LeaveFormU1 <Availability Step 2: Select leave form function>
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);

            var winRtData = new List<dynamic>();
            foreach (var item in
                perfView.Where(w => w.MonitorName.Match("WINRT.*Availability", RegexOptions.IgnoreCase))
                    .Select(s => new { s.MonitorName, s.Value, s.ModificationTime }))
            {
                var matches = item.MonitorName.RegMatchs(pattern);
                Match match = matches[0];
                var group = string.Empty;
                var step = string.Empty;
                var description = string.Empty;
                if (match.Groups[3].Success)
                {
                    group = match.Groups[3].Value + "_" + match.Groups[2].Value;
                    step = match.Groups[4].Value;
                    description = match.Groups[5].Value.Trim();
                }
                else
                {
                    group = match.Groups[6].Value + "_" + match.Groups[7].Value;
                    step = match.Groups[8].Value;
                    description = match.Groups[9].Value.Trim();
                }

                AlertState alert = (item.Value == 0) ? AlertState.OffLine : AlertState.OnLine;
                var alertColor = (item.Value == 0) ? config.OffLineColor : config.OnLineColor;

                winRtData.Add(
                    new
                        {
                            group = group.MultipleReplace(replace),
                            step = step.MultipleReplace(replace),
                            description = description.MultipleReplace(replace),
                            AlertState = alert,
                            AlertDescription = alert.ToString(),
                            AlertColor = alertColor,
                            item.ModificationTime,
                            item.MonitorName
                        });
            }
            //winRtData;
            if (!winRtData.Any())
            {
                return new TopNAnalysisView();
            }

            var groupTable = new DataTable();

            groupTable.Columns.Add("DisplayName");
            groupTable.Columns.Add("ModificationTime", typeof(DateTime));
            groupTable.Columns.Add("AlertState", typeof(AlertState));
            groupTable.Columns.Add("AlertColor");
            groupTable.Columns.Add("AlertDescription");

            foreach (var step in winRtData.Select(s => s.step).Distinct())
            {
                groupTable.Columns.Add(step, step.GetType());
                groupTable.Columns.Add(step + "AlertState");
                groupTable.Columns.Add(step + "AlertColor");
                groupTable.Columns.Add(step + "ModificationTime");
            }

            foreach (var group in winRtData.GroupBy(d => d.group).Select(g => new { Group = g.Key, Data = g.ToList() }))
            {
                var typed =
                    group.Data.GroupBy(g => g.step).Select(s => new { Step = s.Key, value = s.ToList() }).ToList();

                var maxCount = typed.Max(t => t.value.Count);
                for (var i = 0; i < maxCount; i++)
                {
                    var row = groupTable.NewRow();
                    row["DisplayName"] = group.Group;
                    row["ModificationTime"] = group.Data.Max(m => m.ModificationTime);
                    var thisAlert = group.Data.OrderBy(o => o.AlertState).First();
                    row["AlertState"] = thisAlert.AlertState;
                    row["AlertDescription"] = thisAlert.AlertDescription;
                    row["AlertColor"] = thisAlert.AlertColor;

                    foreach (var value in typed)
                    {
                        if (value.value.Count > i)
                        {
                            var detail = value.value[i];

                            row[value.Step] = detail.description;
                            row[value.Step + "AlertState"] = detail.AlertState;
                            row[value.Step + "AlertColor"] = detail.AlertColor;
                            row[value.Step + "ModificationTime"] = detail.ModificationTime;
                        }
                    }
                    groupTable.Rows.Add(row);
                }
            }
            var winRtFormat = groupTable.ToDynamic();

            var topAnalysis = new TopNAnalysisView
                                  {
                                      TotalCount = winRtFormat.Count(),
                                      AlertState = winRtData.Min(a => (int)a.AlertState),
                                      AlertStateColor =
                                          winRtData.Min(a => a.AlertState) == AlertState.OffLine
                                              ? config.OffLineColor
                                              : config.OnLineColor,
                                      LastUpdateTime = winRtData.Max(m => m.ModificationTime),
                                      AlertSummary =
                                          {
                                              OnLineCount =
                                                  winRtFormat.Count(
                                                      s =>
                                                      s.AlertState == (int)AlertState.OnLine),
                                              OffLineCount =
                                                  winRtFormat.Count(
                                                      s =>
                                                      s.AlertState == (int)AlertState.OffLine),
                                              UnKnownCount =
                                                  winRtFormat.Count(
                                                      s =>
                                                      s.AlertState == (int)AlertState.Unknown),
                                              TotalCount = winRtFormat.Count()
                                          },
                                      TopNArray =
                                          winRtFormat.OrderBy(o => o.AlertState)
                                          .ThenByDescending(o => o.ModificationTime)
                                          .ToList()
                                  };

            return topAnalysis;
        }
    }
}