namespace FsWeb.WebApp.Modules.Modules.sdata.Fpg
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text.RegularExpressions;

    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.WebApp.Modules.Helper;

    #endregion

    public static class FpgExtensions
    {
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
                            step = group.MultipleReplace(replace),
                            description = group.MultipleReplace(replace),
                            AlertState = alert,
                            AlertDescription = alert.ToString(),
                            AlertColor = alertColor,
                            item.ModificationTime,
                            item.MonitorName
                        });
            }
            //winRtData;

            var groupTable = new DataTable();

            groupTable.Columns.Add("DisplayName");
            groupTable.Columns.Add("ModificationTime");
            groupTable.Columns.Add("AlertState");
            groupTable.Columns.Add("AlertColor");
            groupTable.Columns.Add("AlertDescription");

            foreach (var step in winRtData.GroupBy(s => s.step).Select(s => s.Key))
            {
                groupTable.Columns.Add(step);
                groupTable.Columns.Add(step + "AlertState");
                groupTable.Columns.Add(step + "AlertColor");
                groupTable.Columns.Add(step + "ModificationTime");
            }

            foreach (var group in winRtData.GroupBy(d => d.group).Select(g => new { Group = g.Key, Data = g.ToList() }))
            {
                var typed =
                    group.Data.GroupBy(g => g.step).Select(s => new { Step = s.Key, value = s.ToList() }).ToList();

                //foreach (var type in typed)
                //{
                //    groupTable.Columns.Add(type.Step);
                //}
                var maxCount = typed.Max(t => t.value.Count);
                for (var i = 0; i < maxCount; i++)
                {
                    var row = groupTable.NewRow();
                    row["DisplayName"] = group.Group;
                    row["ModificationTime"] = group.Data.Max(m => m.ModificationTime);
                    var thisAlert = group.Data.OrderByDescending(o => o.AlertState).First();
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
            var winRtFormat = groupTable.AsEnumerable().ToList<dynamic>();

            //var winRtFormat =
            //    winRtData.OrderByDescending(o => o.ModificationTime)
            //        .GroupBy(s => new { s.group })
            //        .Select(
            //            g =>
            //            new
            //                {
            //                    DisplayName = g.Key.group,
            //                    Step1 = g.Where(s => s.step == "Step 1").Select(s => s.description).FirstOrDefault(),
            //                    Step1AlertState =
            //                g.Where(s => s.step == "Step 1")
            //                .Select(s => s.AlertState)
            //                .DefaultIfEmpty(AlertState.Unknown)
            //                .First(),
            //                    Step2 = g.Where(s => s.step == "Step 2").Select(s => s.description).FirstOrDefault(),
            //                    Step2AlertState =
            //                g.Where(s => s.step == "Step 2")
            //                .Select(s => s.AlertState)
            //                .DefaultIfEmpty(AlertState.Unknown)
            //                .First(),
            //                    Step3 = g.Where(s => s.step == "Step 3").Select(s => s.description).FirstOrDefault(),
            //                    Step3AlertState =
            //                g.Where(s => s.step == "Step 3")
            //                .Select(s => s.AlertState)
            //                .DefaultIfEmpty(AlertState.Unknown)
            //                .First(),
            //                    ModificationTime = g.Max(m => m.ModificationTime),
            //                    AlertState = g.Min(a => a.AlertState) ?? AlertState.Unknown
            //                })
            //        .ToList();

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
                                                  winRtData.Count(
                                                      s => s.AlertState == AlertState.OnLine),
                                              OffLineCount =
                                                  winRtData.Count(
                                                      s => s.AlertState == AlertState.OffLine),
                                              UnKnownCount =
                                                  winRtData.Count(
                                                      s => s.AlertState == AlertState.Unknown),
                                              TotalCount = winRtData.Count()
                                          },
                                      TopNArray = winRtFormat.DataShapedObject()

                                      //TopNArray =
                                      //    winRtFormat.Select(
                                      //        s =>
                                      //        new FpgWinRtView
                                      //            {
                                      //                DisplayName = s.DisplayName.MultipleReplace(replace),
                                      //                Step1 = s.Step1.MultipleReplace(replace),
                                      //                Step1AlertState =
                                      //                    s.Step1AlertState.ToString().MultipleReplace(replace),
                                      //                Step1AlertColor =
                                      //                    (s.Step1AlertState
                                      //                     == AlertState.OffLine)
                                      //                        ? config.OffLineColor
                                      //                        : (s.Step1AlertState
                                      //                           == AlertState.OnLine)
                                      //                              ? config.OnLineColor
                                      //                              : config.UnkownColor,
                                      //                Step2 = s.Step2.MultipleReplace(replace),
                                      //                Step2AlertState =
                                      //                    s.Step2AlertState.ToString().MultipleReplace(replace),
                                      //                Step2AlertColor =
                                      //                    (s.Step2AlertState
                                      //                     == AlertState.OffLine)
                                      //                        ? config.OffLineColor
                                      //                        : (s.Step2AlertState
                                      //                           == AlertState.OnLine)
                                      //                              ? config.OnLineColor
                                      //                              : config.UnkownColor,
                                      //                Step3 = s.Step3.MultipleReplace(replace),
                                      //                Step3AlertState =
                                      //                    s.Step3AlertState.ToString().MultipleReplace(replace),
                                      //                Step3AlertColor =
                                      //                    (s.Step3AlertState
                                      //                     == AlertState.OffLine)
                                      //                        ? config.OffLineColor
                                      //                        : (s.Step3AlertState
                                      //                           == AlertState.OnLine)
                                      //                              ? config.OnLineColor
                                      //                              : config.UnkownColor,
                                      //                ModificationTime = s.ModificationTime,
                                      //                AlertState = s.AlertState,
                                      //                AlertColor =
                                      //                    (s.Step1AlertState
                                      //                     == AlertState.OffLine)
                                      //                        ? config.OffLineColor
                                      //                        : (s.Step1AlertState
                                      //                           == AlertState.OnLine)
                                      //                              ? config.OnLineColor
                                      //                              : config.UnkownColor
                                      //            })
                                      //    .AsQueryable()
                                      //    .ApplySort(config.Sort)
                                      //    .DataShapedObject()
                                  };

            return topAnalysis;
        }
    }
}