using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class ApiRequestExtensions
    {
        public static ApiRequestConfig ApplyColorSchema(this ApiRequestConfig config, IWebAppRepository repo)
        {
            if (config.IsNull())
            {
                return null;
            }

            var dbConfig = repo.GetFsDashboardConfigCache();
            if (config.CriticalColor.IsEmpty())
            {
                config.CriticalColor = dbConfig["CriticalColor"];
            }
            if (config.OnLineColor.IsEmpty())
            {
                config.OnLineColor = dbConfig["OnLineColor"];
            }
            if (config.WarnColor.IsEmpty())
            {
                config.WarnColor = dbConfig["WarningColor"];
            }
            if (config.UnkownColor.IsEmpty())
            {
                config.UnkownColor = dbConfig["UnknownColor"];
            }
            if (config.InfoColor.IsEmpty())
            {
                config.InfoColor = dbConfig["InformationColor"];
            }
            if (config.OffLineColor.IsEmpty())
            {
                config.OffLineColor = dbConfig["OffLineColor"];
            }
            if (config.MaColor.IsEmpty())
            {
                config.MaColor = dbConfig["MaintenanceColor"];
            }
            if (config.NaColor.IsEmpty())
            {
                config.NaColor = dbConfig["notAvailableColor"];
            }

            return config;
        }

        public static ApiRequestConfig ApplyColorRange(this ApiRequestConfig config, AnalysisValue analysisValue)
        {
            //config.LowValue.HasValue && 
            if (config.MiddleValue.HasValue && config.HighValue.HasValue)
            {
                //if(config.LowValue > config.HighValue)
                //{
                //    //inverse
                //    config.CriticalRange.Min = config.HighValue;
                //    config.WarnRange.Max = config.LowValue;
                //    config.WarnRange.Min = config.
                //}
                //else
                //{
                //normal
                if (config.MaxValue.HasValue)
                {
                    config.CriticalRange.Max = config.MaxValue;
                }
                config.CriticalRange.Min = config.HighValue;
                config.WarnRange.Max = config.HighValue;
                config.WarnRange.Min = config.MiddleValue;
                config.InfoRange.Max = config.MiddleValue;
                if (config.MinValue.HasValue)
                {
                    config.InfoRange.Min = config.MinValue;
                }
                //}
            }
            if (!config.CriticalRange.IsComplete())
            {
                if (!config.CriticalRange.IsRangeComplete())
                {
                    config.CriticalRange.Min = analysisValue.ThirdQuartile;
                }
                if (config.CriticalRange.HtmlColor.IsEmpty())
                {
                    config.CriticalRange.HtmlColor = config.CriticalColor;
                }
            }
            if (!config.CriticalRange.Max.HasValue)
            {
                config.CriticalRange.Max = (config.CriticalRange.Min < analysisValue.Max)
                    ? analysisValue.Max
                    : config.CriticalRange.Min;
            }
            if (!config.WarnRange.IsComplete())
            {
                if (!config.WarnRange.IsRangeComplete())
                {
                    config.WarnRange.Max = config.CriticalRange.Min ?? analysisValue.ThirdQuartile;
                    config.WarnRange.Min = analysisValue.Mean;
                }
                if (config.WarnRange.HtmlColor.IsEmpty())
                {
                    config.WarnRange.HtmlColor = config.WarnColor;
                }
            }
            if (config.WarnRange.Max.HasValue)
            {
                config.WarnRange.Max = config.CriticalRange.Min ?? analysisValue.Mean;
            }
            if (!config.InfoRange.IsComplete())
            {
                if (!config.InfoRange.IsRangeComplete())
                {
                    config.InfoRange.Max = config.WarnRange.Min ?? analysisValue.Mean;
                }
                if (config.InfoRange.HtmlColor.IsEmpty())
                {
                    config.InfoRange.HtmlColor = config.InfoColor;
                }
            }
            config.AddColorRange(config.CriticalRange);
            config.AddColorRange(config.WarnRange);
            config.AddColorRange(config.InfoRange);

            return config;
        }

        public static ApiRequestConfig AddColorRange(this ApiRequestConfig config, ColorRange colorRange)
        {
            if (!config.ColorRanges.IsExists(colorRange))
            {
                config.ColorRanges.Add(colorRange);
            }
            return config;
        }

        public static bool IsExists(this List<ColorRange> colorRanges, ColorRange colorRange)
        {
            return colorRanges.Any(range => range.Range().Equals(colorRange.Range()));
        }
    }
}