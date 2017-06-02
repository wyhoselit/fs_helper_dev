using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class FsHealthStateViewExtensions
    {

        public static TopNHealthStateAnalysisView ApplyAnalysisView(this TopNHealthStateAnalysisView analysisView 
            ,ApiRequestConfig requestConfig)
        {
            if (analysisView.TotalCount <= 0) return analysisView;

            requestConfig = requestConfig
                    .ApplyColorRange(analysisView.AnalysisValue);

            analysisView.ApiRequestConfig = requestConfig;
            analysisView.AnalysisValue = analysisView.AnalysisValue
                .ApplyFormat(requestConfig);

            analysisView.HealthStateView = analysisView.HealthStateView
                .ApplyReplace(requestConfig)
                .ApplySort(requestConfig.Sort)
                .ApplyRowNumber()
                .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                .Take(requestConfig.PageSize)
                .ToList()
                ;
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

        public static List<FsHealthStateView> ApplyReplace(
            this IEnumerable<FsHealthStateView> stateViews,
            ApiRequestConfig config)
        {
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
            if (replace.IsNull()) return stateViews.ToList();

            return
                stateViews.Select(
                    p =>
                    {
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