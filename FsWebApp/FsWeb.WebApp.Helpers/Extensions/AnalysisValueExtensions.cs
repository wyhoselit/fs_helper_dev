using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using log4net;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class AnalysisValueExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static AnalysisValueView ToAnalysisValueView(this AnalysisValue analysisValue, ApiRequestConfig config)
        {
            var sampleCountColor = string.Empty;
            try
            {
                if (config.SampleCount.HasValue)
                {
                    sampleCountColor = (config.SampleCount.Value == analysisValue.SampleCount)
                        ? config.OnLineColor
                        : config.OffLineColor;
                }
            }
            catch (Exception exp)
            {
              Logger.Error($"ToAnalysisValueView: sampleCount Error: config{config.SampleCount}; analysisValue: {analysisValue.SampleCount}", exp);
            }
           

            return new AnalysisValueView
            {
                Avg = analysisValue.Avg,
                AvgColor = analysisValue.Avg.GetValueColor(config),
                CompleteCase = analysisValue.CompleteCase,
                CompleteCaseColor =  
                    (analysisValue.CompleteCase == analysisValue.SampleCount) ? config.OnLineColor : config.OffLineColor,
                FirstQuartile = analysisValue.FirstQuartile,
                FirstQuartileColor = analysisValue.FirstQuartile.GetValueColor(config),
                InterQuartileRangeColor  = analysisValue.InterQuartileRange.GetValueColor(config),
                Max = analysisValue.Max,
                MaxColor = analysisValue.Max.GetValueColor(config),
                Median = analysisValue.Median,
                MedianColor = analysisValue.Median.GetValueColor(config),
                Mean = analysisValue.Mean,
                MeanColor = analysisValue.Mean.GetValueColor(config),
                Min = analysisValue.Min,
                MinColor = analysisValue.Min.GetValueColor(config),
                StandardDeviation = analysisValue.StandardDeviation,
                StandardDeviationColor = analysisValue.StandardDeviation.GetValueColor(config),
                ThirdQuartile = analysisValue.ThirdQuartile,
                ThirdQuartileColor = analysisValue.ThirdQuartile.GetValueColor(config),
                Sum = analysisValue.Sum,
                SumColor = analysisValue.Sum.GetValueColor(config),
                RangeColor = analysisValue.Range.GetValueColor(config),
                SampleCountColor = sampleCountColor
            };
        }

        public static TopNPerfAnalysisView ApplyAlertState(this TopNPerfAnalysisView analysisView, ApiRequestConfig requestConfig)
        {
            if (analysisView == null ||
                !analysisView.PerformanceView.Any())
            {
                return analysisView;
            }
            analysisView.PerformanceView = analysisView
                                                                        .PerformanceView
                                                                        .ApplyAlertState(requestConfig);
            try
            {
                analysisView.AlertSummary = analysisView.PerformanceView
                    .Select(s => s.AlertState)
                    .GetAlertStateSummary(requestConfig);
            }
            catch (Exception exp)
            {
                Logger.Error(analysisView.PerformanceView
                    .Select(s => s.AlertState).ToJson());
                Logger.Error("ApplyAlertState: AlertSummary Error", exp);
            }

            analysisView.AlertState =
                analysisView.PerformanceView.Min(m => m.AlertState);
            var config = FsDashboardRepository.FsDbConfig;
            analysisView.AlertStateColor = config[AlertState.Unknown + "Color"];
            try
            {
                if (analysisView.AlertState != null)
                {
                    var thisAlertState = (AlertState)(int)analysisView.AlertState;
                    analysisView.AlertStateColor = config[thisAlertState + "Color"];
                }
            }
            catch (Exception)
            {
            }

            return analysisView;

        }

        public static AnalysisValue ApplyFormat(this AnalysisValue analysisValue, ApiRequestConfig config)
        {
            foreach (var propertyInfo in analysisValue.GetAllPropertInfo())
            {
                if (propertyInfo.CanWrite && propertyInfo.PropertyType == typeof (double))
                {
                    var num = propertyInfo.GetValue(analysisValue, null).ToString().ParseOrDefault<double>();
                    num = num.ToString(config.NumFormat).ParseOrDefault(num);

                    propertyInfo.SetValue(analysisValue, num, null);
                }
            }
            return analysisValue;
        }

        public static List<FsPerformanceView> ApplyAlertState(this List<FsPerformanceView> perfList, ApiRequestConfig config)
        {
            //Logger.Debug($"ApplyAlertState: config: {config.ToJson()}");
            if (config.MiddleValue.HasValue)
            {

                var infoRange = new DoubleRange(config.MinValue, config.MiddleValue);
                //Logger.Debug($"ApplyAlertState: Info: {infoRange.Start} - {infoRange.End}");

                perfList
                        .Where(w => infoRange.Includes(w.Value))
                        .Select(s =>
                        {
                            s.AlertState = (double)AlertState.Information;
                            s.AlertStateColor = config.InfoColor;
                            s.AlertStateDesc = AlertState.Information.ToString();
                            return s;
                        }).ToList();
            }
             
            if(config.HighValue.HasValue || config.MiddleValue.HasValue)
            {
                var warnRange = new DoubleRange(config.MiddleValue, config.HighValue);

                //Logger.Debug($"ApplyAlertState: Warn: {warnRange.Start} - {warnRange.End}");
                perfList
                        .Where(w => warnRange.Includes(w.Value))
                        .Select(s =>
                        {
                            s.AlertState = (double)AlertState.Warning;
                            s.AlertStateColor = config.WarnColor;
                            s.AlertStateDesc = AlertState.Warning.ToString();
                            return s;
                        }).ToList();
            }

            if (config.HighValue.HasValue)
            {

                //Logger.Debug($"ApplyAlertState: High: {config.HighValue}");

                perfList
                      .Where(w => w.Value > config.HighValue)
                      .Select(s =>
                      {
                          s.AlertState = (double)AlertState.Critical;
                          s.AlertStateColor = config.CriticalColor;
                          s.AlertStateDesc = AlertState.Critical.ToString();
                          return s;
                      }).ToList();


            }


            return perfList;
        }

        public static string GetValueColor(this double value, ApiRequestConfig config)
        {
            if (config.InfoRange.Range().Includes(value))
            {
                return config.InfoRange.HtmlColor;
                //return value.GetBlendedColor(config.InfoRange.Max.Value, config, config.WarnColor);
            }
            if (config.WarnRange.Range().Includes(value))
            {
                return value.GetBlendedColor(config.WarnRange.Max.Value, config.InfoRange.HtmlColor,
                    config.WarnRange.HtmlColor);
            }
            if (config.CriticalRange.Range().Includes(value))
            {
                if (config.CriticalRange.Max.HasValue)
                {
                    return value.GetBlendedColor(config.CriticalRange.Max.Value, config.WarnRange.HtmlColor,
                        config.CriticalRange.HtmlColor);
                }
                //if (config.CriticalRange.Min.HasValue)
                //{
                //    return value.GetBlendedColor(config.CriticalRange.Min.Value, config.WarnRange.HtmlColor,
                //        config.CriticalRange.HtmlColor);
                //}
            }

            if (config.CriticalRange.Max.HasValue && value > config.CriticalRange.Max.Value)
            {
                return config.CriticalRange.HtmlColor;
            }

            foreach (var colorRange in config.ColorRanges)
            {
                if (colorRange.Range().Includes(value))
                {
                    return colorRange.HtmlColor;
                }
            }

            return config.UnkownColor;
        }
    }
}