using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using log4net;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class FsHealthStateViewExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static void ApplyStateSummaryColor(this HealthStateSummary summary
            , ApiRequestConfig requestConfig
            )
        {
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
            else
            {
                summary.WarningColor = requestConfig.OnLineColor;
                summary.WarningPercentColor = requestConfig.OnLineColor;
            }
            if (summary.InformationCount > 0)
            {
                summary.InformationColor = requestConfig.InfoColor;
                summary.InformationPercentColor = requestConfig.InfoColor;
            }
            else
            {
                summary.InformationColor = requestConfig.OnLineColor;
                summary.InformationPercentColor = requestConfig.OnLineColor;
            }
            //if (summary.OnLineCount > 0)
            //{
            summary.OnLineColor = requestConfig.OnLineColor;
            summary.OnLinePercentColor = requestConfig.OnLineColor;
            //}
            if (summary.UnKnownCount > 0)
            {
                summary.UnKnownColor = requestConfig.UnkownColor;
                summary.UnKnownPercentColor = requestConfig.UnkownColor;
            }
            else
            {
                summary.UnKnownColor = string.Empty;
                summary.UnKnownPercentColor = string.Empty;
            }
        }

        public static TopNHealthStateAnalysisView ApplyAnalysisView(this TopNHealthStateAnalysisView analysisView
            , ApiRequestConfig requestConfig)
        {
            if (analysisView.TotalCount <= 0) return analysisView;

            requestConfig = requestConfig
                .ApplyColorRange(analysisView.AnalysisValue);

            analysisView.ApiRequestConfig = requestConfig;

            //set State Summary Color;
            analysisView.HealthStateSummary
                .ApplyStateSummaryColor(requestConfig);

            analysisView.AnalysisValue = analysisView.AnalysisValue
                .ApplyFormat(requestConfig);
            try
            {
                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort);
            }
            catch (Exception exp)
            {
                Logger.Error("ApplyAnalysisView: ApplyReplace.ApplySort Error", exp);
            }

            try
            {
                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyRowNumber()
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
            }
            catch (Exception exp)
            {
                Logger.Error("ApplyAnalysisView: ApplyRowNumber Error", exp);
            }

            if (requestConfig.Fields.IsNotNull())
            {
                analysisView.TopNArray = analysisView
                    .HealthStateView
                    .DataShapedObject(requestConfig.Fields)
                    ;

                //analysisView.MergeTopNDataTable(analysisView.HealthStateView.ToDataTable(true, requestConfig.Fields));
                //analysisView.TopNArray = analysisView
                //    .HealthStateView
                //    .ToDataTable(true, requestConfig.Fields)
                //    .ToDynamic()
                //    ;
            }
            else
            {
                analysisView.TopNArray = analysisView
                    .HealthStateView
                    .DataShapedObject();
                //analysisView.MergeTopNDataTable(analysisView.HealthStateView.ToDataTable());
                //analysisView.TopNArray = analysisView
                //    .HealthStateView
                //    .ToDataTable()
                //    .ToDynamic();
            }
            if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
            {
                //default 
                analysisView.HealthStateView = new List<FsHealthStateView>();
            }
            return analysisView;
        }

        public static string ConvertCase(this string value, ApiRequestConfig config)
        {
            try
            {
                if (config.ConvertCase.IsEmpty() || value.IsEmpty()) return value;
                //https://support.microsoft.com/en-us/help/312890/how-to-convert-strings-to-lower-upper-or-title-proper-case-by-using-vi
                var cultureInfo = Thread.CurrentThread.CurrentCulture;
                var textInfo = cultureInfo.TextInfo;
                Logger.Debug($"ConvertCase: culture name={cultureInfo.DisplayName} textinfo={textInfo.CultureName}");
                if (config.ConvertCase.Match("lower") || config.ConvertCase.ToLower() == "l")
                    return textInfo.ToLower(value);
                if (config.ConvertCase.Match("upper") || config.ConvertCase.ToLower() == "u")
                    return textInfo.ToUpper(value);
                if (config.ConvertCase.Match("title") || config.ConvertCase.ToLower() == "t")
                    return textInfo.ToTitleCase(value);
            }
            catch (Exception exp)
            {
                Logger.Error($"ConvertCase: {value} to {config.ConvertCase} Error", exp);
            }

            return value;
        }

        public static List<FsHealthStateView> ApplyReplace(
            this IEnumerable<FsHealthStateView> stateViews,
            ApiRequestConfig config)
        {
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
            if (replace.IsNull())
            {
                if (config.ConvertCase.IsEmpty())
                {
                    return stateViews.ToList();
                }
                return stateViews.Select(p =>
                {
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

            return
                stateViews.Select(
                    p =>
                    {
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

        public static List<FsHealthStateView> ApplyRowNumber(
            this IEnumerable<FsHealthStateView> stateViews)
        {
            var rowno = 0;
            return stateViews.Select(
                p =>
                {
                    p.Row = ++rowno;
                    return p;
                }
                ).ToList();
        }
    }
}