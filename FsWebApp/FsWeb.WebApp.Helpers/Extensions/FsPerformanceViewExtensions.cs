using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class FsPerformanceViewExtensions
    {
        public static TopNPerfAnalysisView ApplyAnalysisColor(this TopNPerfAnalysisView perfAnalysisView,
            ApiRequestConfig config)
        {
            if (perfAnalysisView.IsNull() || perfAnalysisView.AnalysisValue.IsNull()) return perfAnalysisView;
            var analysisValue = perfAnalysisView.AnalysisValue;
            perfAnalysisView.AnalysisValueColor = new AnalysisValueColor
            {
                Avg = analysisValue.Avg.GetValueColor(config),
                CompleteCase =
                    (analysisValue.CompleteCase == analysisValue.SampleCount) ? config.OnLineColor : config.OffLineColor,
                FirstQuartile = analysisValue.FirstQuartile.GetValueColor(config),
                InterQuartileRange = analysisValue.InterQuartileRange.GetValueColor(config),
                Max = analysisValue.Max.GetValueColor(config),
                Median = analysisValue.Median.GetValueColor(config),
                Mean = analysisValue.Mean.GetValueColor(config),
                Min = analysisValue.Min.GetValueColor(config),
                StandardDeviation = analysisValue.StandardDeviation.GetValueColor(config),
                ThirdQuartile = analysisValue.ThirdQuartile.GetValueColor(config),
                Sum = analysisValue.Sum.GetValueColor(config),
                Range = analysisValue.Range.GetValueColor(config)
            };
            if (config.SampleCount.HasValue)
            {
                perfAnalysisView.AnalysisValueColor.SampleCount = (config.SampleCount.Value == analysisValue.SampleCount)
                    ? config.OnLineColor
                    : config.OffLineColor;
            }

            return perfAnalysisView;
        }

        public static List<FsPerformanceView> ApplyReplace(
            this List<FsPerformanceView> perfViews,
            ApiRequestConfig config)
        {
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
            if (replace.IsNull())
            {
                return perfViews;
            }

            return perfViews.Select(
                p =>
                {
                    p.ObjectName = p.ObjectName.MultipleReplace(replace);
                    p.Description = p.Description.MultipleReplace(replace);
                    p.DisplayName = p.DisplayName.MultipleReplace(replace);
                    p.FullName = p.FullName.MultipleReplace(replace);
                    p.Group = p.Group.MultipleReplace(replace);
                    p.Host = p.Host.MultipleReplace(replace);
                    p.HostAlias = p.HostAlias.MultipleReplace(replace);
                    p.HostPath = p.HostPath.MultipleReplace(replace);
                    p.Location = p.Location.MultipleReplace(replace);
                    p.MonitorName = p.MonitorName.MultipleReplace(replace);
                    p.Owner = p.Owner.MultipleReplace(replace);
                    p.SourceConnector = p.SourceConnector.MultipleReplace(replace);
                    return p;
                }).ToList();
        }

        public static List<FsPerformanceView> ApplyColor(
            this List<FsPerformanceView> perfViews,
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