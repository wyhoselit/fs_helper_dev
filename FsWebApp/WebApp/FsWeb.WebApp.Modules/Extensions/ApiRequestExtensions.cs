namespace FsWeb.WebApp.Modules.Extensions
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository;

    #endregion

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
            if(config.LowValue.IsNotNull() && config.MiddleValue.IsNotNull() && config.HighValue.IsNotNull())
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
                    //config.CriticalRange.Max = config.HighValue;
                    config.CriticalRange.Min = config.HighValue;
                    config.WarnRange.Max = config.HighValue;
                    config.WarnRange.Min = config.LowValue;
                    config.InfoRange.Max = config.LowValue;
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
                config.CriticalRange.Max = analysisValue.Max;
            }
            if (!config.WarnRange.IsComplete())
            {
                if (!config.WarnRange.IsRangeComplete())
                {
                    config.WarnRange.Max = config.CriticalRange.Min?? analysisValue.ThirdQuartile;
                    config.WarnRange.Min = analysisValue.Mean;
                }
                if (config.WarnRange.HtmlColor.IsEmpty())
                {
                    config.WarnRange.HtmlColor = config.WarnColor;
                }
            }
            if (config.WarnRange.Max.HasValue)
            {
                config.WarnRange.Max = config.CriticalRange.Min?? analysisValue.Mean;
            }
            if (!config.InfoRange.IsComplete())
            {
                if (!config.InfoRange.IsRangeComplete())
                {
                    config.InfoRange.Max = config.WarnRange.Min ??  analysisValue.Mean;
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