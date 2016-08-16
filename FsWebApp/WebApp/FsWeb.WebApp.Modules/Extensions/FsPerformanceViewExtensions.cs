namespace FsWeb.WebApp.Modules.Extensions
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.WebApp.Modules.Helper;

    #endregion

    public static class FsPerformanceViewExtensions
    {
        public static TopNPerfAnalysisView ApplyAnalysisColor(this TopNPerfAnalysisView perfAnalysisView, ApiRequestConfig config)
        {
            if (perfAnalysisView.IsNull() || perfAnalysisView.AnalysisValue.IsNull() ) return perfAnalysisView;
            var analysisValue = perfAnalysisView.AnalysisValue;
            perfAnalysisView.AnalysisValueColor = new AnalysisValueColor()
            {
                Avg = analysisValue.Avg.GetValueColor(config),
                CompleteCase = (analysisValue.CompleteCase == analysisValue.SampleCount) ? config.OnLineColor : config.OffLineColor,
                FirstQuartile = analysisValue.FirstQuartile.GetValueColor(config),
                InterQuartileRange = analysisValue.InterQuartileRange.GetValueColor(config),
                Max = analysisValue.Max.GetValueColor(config),
                Median = analysisValue.Median.GetValueColor(config),
                Mean = analysisValue.Mean.GetValueColor(config),
                Min = analysisValue.Min.GetValueColor(config),
                StandardDeviation = analysisValue.StandardDeviation.GetValueColor(config),
                ThirdQuartile = analysisValue.ThirdQuartile.GetValueColor(config),
                Sum = analysisValue.Sum.GetValueColor(config),
                Range = analysisValue.Range.GetValueColor(config),
            };
            if (config.SampleCount.HasValue)
            {
                perfAnalysisView.AnalysisValueColor.SampleCount = (config.SampleCount.Value == analysisValue.SampleCount) ? config.OnLineColor : config.OffLineColor;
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

        public static string GetValueColor(this double value, ApiRequestConfig config)
        {
            if (config.InfoRange.Range().Includes(value))
            {
                return config.InfoRange.HtmlColor;
                //return value.GetBlendedColor(config.InfoRange.Max.Value, config, config.WarnColor);
            }
            if (config.WarnRange.Range().Includes(value))
            {
                return value.GetBlendedColor(config.WarnRange.Max.Value, config.InfoRange.HtmlColor, config.WarnRange.HtmlColor);
            }
            if (config.CriticalRange.Range().Includes(value))
            {
                return value.GetBlendedColor(config.CriticalRange.Max.Value, config.WarnRange.HtmlColor, config.CriticalRange.HtmlColor);
            }
            
            if (value > config.CriticalRange.Max.Value)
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

        //public static string GetValueColor(this double value, 
        //    AnalysisValue analysisVal, 
        //    ApiRequestConfig config)
        //{
        //    if (config.InfoRange.IsNull())
        //    {
        //        config.InfoRange = new ColorRange(
        //            analysisVal.Min
        //            ,analysisVal.Median
        //            ,config.InfoColor);
        //    }
        //    if (config.ColorRange.IsNull() || !config.ColorRange.Any())
        //    {
        //        config.ColorRange = new[] { analysisVal.Avg, analysisVal.ThirdQuartile };
        //    }
        //    if (config.ColorRange.Count() > 1)
        //    {
        //        return (value <= config.ColorRange[1])
        //                   ? value.GetBlendedColor(
        //                       config.ColorRange[1],
        //                       config.ColorRangeScheme[0],
        //                       config.ColorRangeScheme[1])
        //                   : value.GetBlendedColor(
        //                       analysisVal.Max,
        //                       config.ColorRangeScheme[1],
        //                       config.ColorRangeScheme[2]);
        //    }
        //    return (value <= config.ColorRange[0])
        //               ? value.GetBlendedColor(
        //                   config.ColorRange[0],
        //                   config.ColorRangeScheme[0],
        //                   config.ColorRangeScheme[1])
        //               : value.GetBlendedColor(analysisVal.Max, config.ColorRangeScheme[1], config.ColorRangeScheme[2]);
        //}

        public static AnalysisValue ApplyFormat(this AnalysisValue analysisValue, ApiRequestConfig config)
        {
            foreach (var propertyInfo in analysisValue.GetAllPropertInfo())
            {
                if (propertyInfo.CanWrite && propertyInfo.PropertyType == typeof(double))
                {
                    double num = propertyInfo.GetValue(analysisValue , null).ToString().ParseOrDefault<double>();
                    num =  num.ToString(config.NumFormat).ParseOrDefault(num);

                    propertyInfo.SetValue(analysisValue,num,null);
                }
            }
            return analysisValue;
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
                        double num = p.Value;

                        p.Value = p.Value.ToString(config.NumFormat).ParseOrDefault(num);
                        p.ValueDisplay = num.ToDisplayNumber("", 1000,format:config.NumFormat);
                        return p;
                    }).ToList();
        }
    }
}