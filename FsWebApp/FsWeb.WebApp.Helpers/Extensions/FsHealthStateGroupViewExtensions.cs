using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using log4net;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class FsHealthStateGroupViewExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static TopNHealthStateGroupAnalysisView ApplyAnalysisView(
            this TopNHealthStateGroupAnalysisView analysisView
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


            analysisView.FsGroupByViews = analysisView.FsGroupByViews
                .ApplySort(requestConfig.Sort)
                .ApplyRowNumber()
                .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                .Take(requestConfig.PageSize)
                .ToList()
                ;

            analysisView.SetTopNDataTable(analysisView.FsGroupByViews.ToDataTable(requestConfig));
            analysisView.TopNArray = analysisView.TopNDataTable;

            if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("FsGroupByViews")))
            {
                //default 
                analysisView.FsGroupByViews = new List<FsGroupByView>();
            }
            return analysisView;
        }

        public static DataTable ToDataTable(this IEnumerable<FsGroupByView> gViews, ApiRequestConfig config)
        {
            gViews = gViews.ToList();
            if (gViews.IsNull() || !gViews.Any()) return new DataTable();
            var dataTable = new DataTable();
            try
            {
                var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
                var formatGroupFields = new List<string>();
                var formatStateFields = new List<string>();

                var typeProperty = (new FsGroupByView()).GetProperties()
                    .Where(w => !w.Name.Match("View"))
                    .Select(s => s.Name)
                    .OrderBy(s => s)
                    .ToList();
                var stateProperty = (new FsHealthStateView()).GetProperties()
                    .Select(s => s.Name)
                    .OrderBy(s => s)
                    .ToList();

                var defaultStateView =
                    "DisplayName,FullName,MonitorName,HealthState,HealthStateColor,Url,UpdateTime,ModificationTime"
                        .Split(",");
                if (config.Fields.IsNull() || !config.Fields.Any())
                {
                    formatGroupFields = typeProperty;
                    formatStateFields = defaultStateView.ToList();
                }
                else
                {
                    foreach (var field in config.Fields)
                    {
                        if (stateProperty.Exists(s => s.FastCompare(field.Trim())))
                        {
                            formatStateFields.Add(field.Trim());
                            if (typeProperty.Exists(s => s.FastCompare(field.Trim())))
                            {
                                formatGroupFields.Add(field.Trim());
                            }
                        }
                        else
                        {
                            formatGroupFields.Add(field.Trim());
                        }
                    }
                }

                var numColumn = 2*(formatGroupFields.Count + (formatStateFields.Count*gViews.Max(m => m.TotalCount)));
                var lastFields = new List<string>();
                lastFields.AddRange(formatGroupFields);
                lastFields.AddRange(formatStateFields);
                config.Fields = lastFields.ToArray();

                var fill0 = numColumn.GetTotalDigit();
                for (var index = 0; index < numColumn; index++)
                {
                    var colId = index.ToString().PadLeft(fill0, '0');

                    dataTable.Columns.Add(
                        new DataColumn($"Column_{colId}"));
                }
                foreach (var gView in gViews)
                {
                    var index = 0;
                    var propValue = gView.ParseObjectProperties();

                    var row = new object[numColumn];
                    foreach (var propName in formatGroupFields)
                    {
                        row[index] = "g_" + propName;
                        index++;
                        if (propValue.ContainsKey(propName))
                        {
                            if (propName.Match("GroupByName"))
                            {
                                row[index] = propValue[propName]
                                    .MultipleReplace(replace);
                            }
                            else
                            {
                                row[index] = propValue[propName];
                            }
                        }
                        else
                        {
                            row[index] = string.Empty;
                        }
                        index++;
                    }
                    var s_index = 0;
                    foreach (var stateView in gView.HealthStateView
                        .ApplyReplace(config)
                        .OrderBy(o => o.MonitorName))
                    {
                        var stateValue = stateView.ParseObjectProperties();
                        foreach (var propName in formatStateFields)
                        {
                            row[index] = $"s_{s_index}_{propName}";
                            index++;
                            if (stateValue.ContainsKey(propName))
                            {
                                row[index] = stateValue[propName];
                            }
                            else
                            {
                                row[index] = string.Empty;
                            }
                            index++;
                        }
                        s_index++;
                    }
                    dataTable.Rows.Add(row);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("ToDataTable Error", exp);
            }

            return dataTable;
        }

        public static List<FsGroupByView> ApplyReplace(
            this IEnumerable<FsGroupByView> stateViews,
            ApiRequestConfig config)
        {
            var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
            if (replace.IsNull())
            {
                if (config.ConvertCase.IsEmpty())
                    return stateViews.ToList();
                return
                    stateViews.Select(
                        p =>
                        {
                            foreach (var view in p.HealthStateView)
                            {
                                view.Description = view.Description.ConvertCase(config);
                                view.DisplayName = view.DisplayName.ConvertCase(config);
                                view.FullName = view.FullName.ConvertCase(config);
                                view.Group = view.Group.ConvertCase(config);
                                view.Host = view.Host.ConvertCase(config);
                                view.HostAlias = view.HostAlias.ConvertCase(config);
                                view.HostPath = view.HostPath.ConvertCase(config);
                                view.Location = view.Location.ConvertCase(config);
                                view.MonitorName = view.MonitorName.ConvertCase(config);
                                view.Owner = view.Owner.ConvertCase(config);
                                view.SourceConnector = view.SourceConnector.ConvertCase(config);
                            }
                            return p;
                        }).ToList();
            }

            return
                stateViews.Select(
                    p =>
                    {
                        foreach (var view in p.HealthStateView)
                        {
                            view.Description = view.Description.MultipleReplace(replace).ConvertCase(config);
                            view.DisplayName = view.DisplayName.MultipleReplace(replace).ConvertCase(config);
                            view.FullName = view.FullName.MultipleReplace(replace).ConvertCase(config);
                            view.Group = view.Group.MultipleReplace(replace).ConvertCase(config);
                            view.Host = view.Host.MultipleReplace(replace).ConvertCase(config);
                            view.HostAlias = view.HostAlias.MultipleReplace(replace).ConvertCase(config);
                            view.HostPath = view.HostPath.MultipleReplace(replace).ConvertCase(config);
                            view.Location = view.Location.MultipleReplace(replace).ConvertCase(config);
                            view.MonitorName = view.MonitorName.MultipleReplace(replace).ConvertCase(config);
                            view.Owner = view.Owner.MultipleReplace(replace).ConvertCase(config);
                            view.SourceConnector = view.SourceConnector.MultipleReplace(replace).ConvertCase(config);
                        }
                        return p;
                    }).ToList();
        }

        public static List<FsGroupByView> ApplyRowNumber(
            this IEnumerable<FsGroupByView> stateViews)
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