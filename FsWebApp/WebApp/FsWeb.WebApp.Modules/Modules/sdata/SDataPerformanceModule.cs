namespace FsWeb.WebApp.Modules
{
    #region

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
    using Nancy.ModelBinding;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text.RegularExpressions;

    using FsWeb.Repository.Status;

    #endregion

    public class SDataPerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataPerformanceModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/performance")
        {
            this.Get["/topNPerfView"] = _ =>
                {
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    //Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    //Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                    var perfView = fsDbRepo
                        .GetFsPerformanceViews(filter)
                            .ApplyReplace(requestConfig)
                            .AsQueryable()
                        .ApplySort(requestConfig.Sort);
                    
                    var totalCount = perfView.Count();
                    if (!perfView.Any())
                    {
                        dataItem.Value = new List<FsPerformanceView>();
                        Logger.WarnFormat("/sdata/performance/topNPerfView: no data.\nFitler{0}", filter.ToJson());
                        return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                    }

                    dataItem.TimeStamp = perfView.Max(o => o.ModificationTime);

                    var analysisValue = perfView.Select(v => v.Value).ToList().GetAnalysisData();
                    requestConfig = requestConfig
                                                .ApplyColorSchema(webAppRepo)
                                                .ApplyColorRange(analysisValue);
                    
                    dataItem.Value =
                        perfView
                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            .ApplyColor(requestConfig)
                            .DataShapedObject(requestConfig.Fields);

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
                    //Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    //Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                    TopNPerfAnalysisView analysisView = fsDbRepo.GetTopNPerformanceAnalysisView(filter);
                    if (!analysisView.PerformanceView.Any())
                    {
                        Logger.WarnFormat("/sdata/performance/topNPerfAnalysisView: no data.\nFitler{0}", filter.ToJson());

                        dataItem.TimeStamp = DateTime.Now;

                        dataItem.Value = analysisView;
                        return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                    }
                    analysisView.Title = requestConfig.Title;

                    var totalCount = analysisView.PerformanceView.Count();
                    requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisView.AnalysisValue);

                    analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                    analysisView = analysisView.ApplyAnalysisColor(requestConfig);

                    analysisView.PerformanceView =
                        analysisView.PerformanceView
                            .ApplyReplace(requestConfig)
                            .AsQueryable()
                            .ApplySort(requestConfig.Sort)
                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            .ApplyColor(requestConfig)
                            ;

                    if (requestConfig.Fields.IsNotNull())
                    {
                        analysisView.TopNArray = analysisView
                                                            .PerformanceView
                                                            .DataShapedObject(requestConfig.Fields)
                                                            ;
                    }
                    else
                    {
                        analysisView.TopNArray = analysisView
                            .PerformanceView
                            .DataShapedObject();
                    }

                    if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("PerformanceView")))
                    {
                        //default 
                        analysisView.PerformanceView = new List<FsPerformanceView>();
                    }
                    analysisView.ApiRequestConfig = requestConfig;
                    dataItem.TimeStamp = analysisView.LastUpdateTime;
                    dataItem.Value = analysisView;
                    //dataItem.ItemType = analysisView.GetType();
                    return Response.AsJson(dataItem)
                        .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                        ;
                };

            this.Get["/topNPerfAnalysisView/{getProp}"] = _ =>
                {
                    //var model = this.Bind<DynamicDictionary>();
                    //Logger.Debug("Bind Model. "+ model.ToJson());

                    //Binding request.
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    //Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                    string getProp = _.getProp;
                    //Logger.Debug("getProp: " + getProp);

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                    if (getProp.Match("title"))
                    {
                        dataItem.Value = requestConfig.Title;
                        return Response.AsJson(dataItem);
                    }

                    var analysisView = fsDbRepo.GetTopNPerformanceAnalysisView(filter);
                    

                    if (getProp.Match(@"PerformanceView\."))
                    {
                        getProp = getProp.ToLower()
                                        .Replace("PerformanceView.".ToLower(), "PerformanceView_0.");
                    }
                    var pattern = @"^(.*)\[(\d+)\]|(.*)_(\d+)";
                    if (getProp.Match(","))
                    {
                        foreach (var thisProp in getProp.Split(","))
                        {
                            if (thisProp.Match(pattern))
                            {
                                var matches = thisProp.RegMatchs(pattern);
                                Match match = matches[0];
                                int index = int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value); //the regex guarantees that the second group is an integer, so no further check is needed
                                if (index > 0)
                                {
                                    //from 0
                                    if (requestConfig.PageSize <= index)
                                    {
                                            requestConfig.PageSize = index + 1;
                                    }
                                }

                            }
                        }
                    }
                    else
                    {
                        if (getProp.Match(pattern))
                        {
                            var matches = getProp.RegMatchs(pattern);
                            Match match = matches[0];
                            int index = int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value); //the regex guarantees that the second group is an integer, so no further check is needed
                            if (index > 0)
                            {
                                //from 0
                                if (requestConfig.PageSize <= index)
                                {
                                    requestConfig.PageSize = index + 1;
                                }
                            }

                        }
                    }
                    
                    var totalCount = analysisView.PerformanceView.Count();

                    requestConfig = requestConfig
                                                .ApplyColorSchema(webAppRepo)
                                                .ApplyColorRange(analysisView.AnalysisValue);
                    
                    analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);


                    analysisView.ApiRequestConfig = requestConfig;

                    analysisView.PerformanceView =
                        analysisView.PerformanceView
                            .ApplyReplace(requestConfig)
                        .AsQueryable()
                            .ApplySort(requestConfig.Sort)
                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            .ApplyColor(requestConfig);
                    if (requestConfig.Fields.IsNotNull())
                    {
                        analysisView.TopNArray = analysisView
                                                            .PerformanceView
                                                            .DataShapedObject(requestConfig.Fields);
                    }
                    else
                    {
                        analysisView.TopNArray = analysisView
                                                            .PerformanceView
                                                            .DataShapedObject();
                    }

                    object propValue = null;
                    Logger.Debug("GetProp:" + getProp);

                    try
                    {
                        if (getProp.Match(","))
                        {
                            string thisValue = string.Empty;
                            foreach (var thisProp in getProp.Split(","))
                            {
                                thisValue = thisValue.AddString(analysisView.GetPropertyValue(thisProp).ToString() + " ");
                            }
                            propValue = thisValue;
                        }
                        else
                        {
                            propValue = analysisView.GetPropertyValue(getProp);
                        }
                    }
                    catch (Exception)
                    {
                        
                        //throw;
                    }
                   
                    if (propValue.IsNull())
                    {
                        dataItem.Value = -1;
                        return Response.AsJson(dataItem, HttpStatusCode.BadRequest);
                    }

                    if (propValue is DateTime)
                    {
                        dataItem.DisplayName = ((DateTime)propValue).ToRelativeShortString();
                    }
                    

                    
                    dataItem.TimeStamp = analysisView.LastUpdateTime;
                    
                    dataItem.Value = propValue;
                    

                   
                    //dataItem.ItemType = propValue.GetType();
                    return Response.AsJson(dataItem)
                       .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                    
                };
        }
    }
}