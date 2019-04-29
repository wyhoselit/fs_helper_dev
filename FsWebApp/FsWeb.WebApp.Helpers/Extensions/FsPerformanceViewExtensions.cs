using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using log4net;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class FsPerformanceViewExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static void ApplyFormatAnalysisView(this TopNPerfAnalysisView analysisView
            , ApiRequestConfig requestConfig)
        {
            if (analysisView.TotalCount <= 0) return;

            requestConfig = requestConfig
                .ApplyColorRange(analysisView.AnalysisValue);
            analysisView.ApiRequestConfig = requestConfig;
            analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);
            //Set Health State Color.
            analysisView.HealthStateSummary
                .ApplyStateSummaryColor(requestConfig);

            analysisView = analysisView.ApplyAnalysisColor(requestConfig);

            analysisView.PerformanceView =
                analysisView.PerformanceView
                    .ApplyReplace(requestConfig);


            analysisView.PerformanceView = analysisView.PerformanceView
                .ApplySort(requestConfig.Sort)
                .ApplyRowNumber()
                .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                .Take(requestConfig.PageSize)
                .ApplyColor(requestConfig)
                ;
            //set alert state to first value state. after sort and 
            var topValue = analysisView.PerformanceView.First();
            analysisView.AlertState = topValue.AlertState;
            analysisView.AlertStateColor = topValue.AlertStateColor;

            if (requestConfig.Fields.IsNotNull())
            {
                analysisView.TopNArray = analysisView
                    .PerformanceView
                    .DataShapedObject(requestConfig.Fields)
                    ;
            }
            else
            {
                analysisView.TopNArray = analysisView
                    .PerformanceView
                    .DataShapedObject();
            }

            if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("PerformanceView")))
            {
                //default 
                analysisView.PerformanceView = new List<FsPerformanceView>();
            }

            //return analysisView;
        }

        public static HealthStateSummary GetAlertStateSummary(this IEnumerable<double?> alertState
            , ApiRequestConfig requestConfig)
        {
            alertState = alertState.ToList();
            if (alertState.IsNull() || !alertState.Any()) return new HealthStateSummary();

            try
            {
                var summary = new HealthStateSummary
                {
                    TotalCount = alertState.Count(),
                    CriticalCount =
                        alertState.Count(s => s == (double) AlertState.Critical),
                    WarningCount =
                        alertState.Count(s => s == (double) AlertState.Warning),
                    InformationCount =
                        alertState.Count(s => s == (double) AlertState.Information),
                    OffLineCount =
                        alertState.Count(s => s == (double) AlertState.OffLine || s == (double) AlertState.Critical),
                    OnLineCount =
                        alertState.Count(
                            s =>
                                s == (double) AlertState.OnLine || s == (double) AlertState.Information ||
                                s == (double) AlertState.Warning),
                    UnKnownCount =
                        alertState.Count(s => s == null || s == (double) AlertState.Unknown)
                };

                if (summary.CriticalCount > 0)
                {
                    summary.CriticalColor = requestConfig.CriticalColor;
                    summary.CriticalPercentColor = requestConfig.CriticalColor;
                    summary.NotCriticalPercentColor = requestConfig.CriticalColor;
                }
                else
                {
                    summary.NotCriticalPercentColor = requestConfig.OnLineColor;
                }
                if (summary.WarningCount > 0)
                {
                    summary.WarningColor = requestConfig.WarnColor;
                    summary.WarningPercentColor = requestConfig.WarnColor;
                }

                if (summary.OnLineCount > 0)
                {
                    summary.OnLineColor = requestConfig.OnLineColor;
                    summary.OnLinePercentColor = requestConfig.OnLineColor;
                }
                if (summary.InformationCount > 0)
                {
                    summary.InformationColor = requestConfig.InfoColor;
                    summary.InformationPercentColor = requestConfig.InfoColor;
                }
                if (summary.UnKnownCount > 0)
                {
                    summary.UnKnownColor = requestConfig.UnkownColor;
                    summary.UnKnownPercentColor = requestConfig.UnkownColor;
                }

                return summary;
            }
            catch (Exception exp)
            {
                Logger.Error("GetHealthStateSummary: Error", exp);
                return new HealthStateSummary();
            }
        }

        public static TopNPerfAnalysisView ApplyAnalysisColor(this TopNPerfAnalysisView perfAnalysisView,
            ApiRequestConfig config)
        {
            if (perfAnalysisView.IsNull() || perfAnalysisView.AnalysisValue.IsNull()) return perfAnalysisView;
            var analysisValue = perfAnalysisView.AnalysisValue;
            perfAnalysisView.AnalysisValueView = analysisValue.ToAnalysisValueView(config);

            return perfAnalysisView;
        }

        public static List<FsPerformanceView> ApplyRowNumber(
            this IEnumerable<FsPerformanceView> perfViews)
        {
            var rowno = 0;
            return perfViews.Select(
                p =>
                {
                    p.Row = ++rowno;
                    return p;
                }
                ).ToList();
        }

        public static List<FsPerformanceView> ApplyReplace(
            this IEnumerable<FsPerformanceView> perfViews,
            ApiRequestConfig config)
        {
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
            if (replace.IsNull())
            {
                if (config.ConvertCase.IsEmpty())
                {
                    return perfViews.ToList();
                }

                return perfViews.Select(
                    p =>
                    {
                        p.ObjectName = p.ObjectName.ConvertCase(config);
                        p.Description = p.Description.ConvertCase(config);
                        p.DisplayName = p.DisplayName.ConvertCase(config);
                        p.FullName = p.FullName.ConvertCase(config);
                        p.Group = p.Group.ConvertCase(config);
                        p.Host = p.Host.ConvertCase(config);
                        p.HostAlias = p.HostAlias.ConvertCase(config);
                        p.HostPath = p.HostPath.ConvertCase(config);
                        p.Location = p.Location.ConvertCase(config);
                        p.MonitorName = p.MonitorName.ConvertCase(config);
                        p.Owner = p.Owner.ConvertCase(config);
                        p.SourceConnector = p.SourceConnector.ConvertCase(config);
                        return p;
                    }).ToList();
            }

            return perfViews.Select(
                p =>
                {
                    p.ObjectName = p.ObjectName.MultipleReplace(replace).ConvertCase(config);
                    p.Description = p.Description.MultipleReplace(replace).ConvertCase(config);
                    p.DisplayName = p.DisplayName.MultipleReplace(replace).ConvertCase(config);
                    p.FullName = p.FullName.MultipleReplace(replace).ConvertCase(config);
                    p.Group = p.Group.MultipleReplace(replace).ConvertCase(config);
                    p.Host = p.Host.MultipleReplace(replace).ConvertCase(config);
                    p.HostAlias = p.HostAlias.MultipleReplace(replace).ConvertCase(config);
                    p.HostPath = p.HostPath.MultipleReplace(replace).ConvertCase(config);
                    p.Location = p.Location.MultipleReplace(replace).ConvertCase(config);
                    p.MonitorName = p.MonitorName.MultipleReplace(replace).ConvertCase(config);
                    p.Owner = p.Owner.MultipleReplace(replace).ConvertCase(config);
                    p.SourceConnector = p.SourceConnector.MultipleReplace(replace).ConvertCase(config);
                    return p;
                }).ToList();
        }

        public static List<FsPerformanceView> ApplyColor(
            this IEnumerable<FsPerformanceView> perfViews,
            ApiRequestConfig config)
        {
            return perfViews.Select(
                p =>
                {
                    p.ValueColor = p.Value.GetValueColor(config);
                    //apply numformat
                    var num = p.Value;

                    p.Value = p.Value.ToString(config.NumFormat).ParseOrDefault(num);
                    p.ValueDisplay = num.ToDisplayNumber("", 1000, format: config.NumFormat);
                    return p;
                }).ToList();
        }
    }
}