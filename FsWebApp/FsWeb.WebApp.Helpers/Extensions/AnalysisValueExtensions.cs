using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class AnalysisValueExtensions
    {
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
            perfList
                    .Where(w => config.InfoRange.Range().Includes(w.Value))
                    .Select(s =>
                    {
                        s.AlertState = (double) AlertState.Information;
                        s.AlertStateColor = config.InfoColor;
                        s.AlertStateDesc = AlertState.Information.ToString();
                        return s;
                    }).ToList();
            perfList
                    .Where(w => config.WarnRange.Range().Includes(w.Value))
                    .Select(s =>
                    {
                        s.AlertState = (double)AlertState.Warning;
                        s.AlertStateColor = config.WarnColor;
                        s.AlertStateDesc = AlertState.Warning.ToString();
                        return s;
                    }).ToList();

            perfList
                    .Where(w => config.CriticalRange.Range().Includes(w.Value) || w.Value >= config.CriticalRange.Min)
                    .Select(s =>
                    {
                        s.AlertState = (double)AlertState.Critical;
                        s.AlertStateColor = config.CriticalColor;
                        s.AlertStateDesc = AlertState.Critical.ToString();
                        return s;
                    }).ToList();
            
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
                return value.GetBlendedColor(config.CriticalRange.Max.Value, config.WarnRange.HtmlColor,
                    config.CriticalRange.HtmlColor);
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
    }
}