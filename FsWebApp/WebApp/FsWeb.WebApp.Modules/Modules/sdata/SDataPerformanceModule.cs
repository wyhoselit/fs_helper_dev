namespace FsWeb.WebApp.Modules
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Statistics;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Extensions;
    using FsWeb.WebApp.Modules.Helper;

    using log4net;

    using Nancy;
    using Nancy.Helpers;
    using Nancy.ModelBinding;

    #endregion

    public class SDataPerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataPerformanceModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/performance")
        {
            var dbConfig = webAppRepo.GetFsDashboardConfigCache();


            this.Get["/topNPerfView"] = _ =>
                {
                   
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                    var perfView = fsDbRepo.GetFsPerformanceViews(filter).AsQueryable().ApplySort(requestConfig.Sort);
                    var totalCount = perfView.Count();
                    if (!perfView.Any())
                    {
                        dataItem.Value = new List<FsPerformanceView>();

                        return Response.AsJson(dataItem, HttpStatusCode.NoContent);
                    }
                    
                    dataItem.TimeStamp = perfView.OrderBy(o => o.ModificationTime).Last().ModificationTime;


                    if (requestConfig.ColorRangeScheme.IsNull() || !requestConfig.ColorRangeScheme.Any())
                    {
                        requestConfig.ColorRangeScheme = new[]
                                                             {
                                                                 dbConfig["informationcolor"],
                                                                 dbConfig["warningcolor"],
                                                                 dbConfig["criticalcolor"]
                                                             };
                    }
                    var analysisValue = perfView.Select(v => v.Value).ToList().GetAnalysisData();


                    
                    dataItem.Value =
                        perfView
                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            .ApplyReplace(requestConfig)
                            .ApplyColor(analysisValue, requestConfig);

                    return Response
                        .AsJson(dataItem)
                            .WithHeader("X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                            )
                            ;
                };

            this.Get["/topNPerfAnalysisView"] = _ =>
                {
                    //Binding Request.

                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertState,-modificationTime";

                    var analysisView = fsDbRepo.GetTopNPerformanceAnalysisView(filter);
                    if (!analysisView.PerformanceView.Any())
                    {
                        return Response.AsJson(analysisView, HttpStatusCode.NoContent);
                    }

                    var totalCount = analysisView.PerformanceView.Count();
                    if (requestConfig.ColorRangeScheme.IsNull() || !requestConfig.ColorRangeScheme.Any())
                    {
                        requestConfig.ColorRangeScheme = new[]
                                                             {
                                                                 dbConfig["informationcolor"],
                                                                 dbConfig["warningcolor"],
                                                                 dbConfig["criticalcolor"]
                                                             };
                    }

                    analysisView.PerformanceView =
                        analysisView.PerformanceView.AsQueryable()
                            .ApplySort(requestConfig.Sort)
                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            .ApplyReplace(requestConfig)
                            .ApplyColor(analysisView.AnalysisValue, requestConfig);
                   
                    dataItem.TimeStamp = analysisView.LastUpdateTime;
                    dataItem.Value = analysisView;
                    //dataItem.ItemType = analysisView.GetType();
                    return Response.AsJson(dataItem)
                        .WithHeaders(
                        this.BindTo(new Dictionary<string, string>())
                        .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                        )
                        ;
                };

            this.Get["/topNPerfAnalysisView/{getProp}"] = _ =>
                {
                    //var model = this.Bind<DynamicDictionary>();
                    //Logger.Debug("Bind Model. "+ model.ToJson());

                    //Binding request.
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                    string getProp = _.getProp;
                    Logger.Debug("getProp: " + getProp);

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertState,-modificationTime";

                    if (getProp.Match("title"))
                    {
                        dataItem.Value = filter.Title;
                        return Response.AsJson(dataItem);
                    }

                    var analysisView = fsDbRepo.GetTopNPerformanceAnalysisView(filter);
                    
                    analysisView.PerformanceView =
                        analysisView.PerformanceView
                        
                        .AsQueryable()
                            .ApplySort(requestConfig.Sort)
                            //.Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            //.Take(requestConfig.PageSize)
                            .ToList();

                    object propValue;
                    if (getProp.Match("valueColor"))
                    {
                        if (requestConfig.ColorRangeScheme.IsNull() || !requestConfig.ColorRangeScheme.Any())
                        {
                            requestConfig.ColorRangeScheme = new []
                                                                 {
                                                                     dbConfig["informationcolor"],
                                                                     dbConfig["warningcolor"],
                                                                     dbConfig["criticalcolor"]
                                                                 };
                        }
                        double value = (double) analysisView.GetPropertyValue(getProp.Replace("valuecolor","value"));
                        propValue = value.GetValueColor(analysisView.AnalysisValue, requestConfig);
                    }
                    else
                    {
                        propValue = analysisView.GetPropertyValue(getProp);
                    }
                    

                    
                        if (propValue is string)
                        {
                            propValue = propValue.ToString()
                                .MultipleReplace(requestConfig.Replace.ReplaceDictionary(requestConfig.SplitBy));
                        }

                    if (propValue.IsNull())
                    {
                        dataItem.Value = -1;
                        return Response.AsJson(dataItem, HttpStatusCode.BadRequest);
                    }

                    
                   
                    if (propValue.IsNumeric())
                    {
                        //formula
                        if (!requestConfig.NumFormat.IsEmpty())
                        {
                            propValue = ((double)propValue).ToString(requestConfig.NumFormat);
                        }
                    }
                    if (propValue is DateTime)
                    {
                        dataItem.DisplayName = ((DateTime)propValue).ToRelativeShortString();
                    }

                    dataItem.TimeStamp = analysisView.LastUpdateTime;
                    dataItem.Value = propValue;
                    dataItem.ItemType = propValue.GetType();
                    return Response.AsJson(dataItem);
                };
        }
    }
}